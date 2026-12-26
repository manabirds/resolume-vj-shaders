/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A sweeping phosphorescent green radar beam rotates across concentric distance rings, leaving fading trails behind sudden target blips.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.8, 8.0);
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.0;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += 6.2831853;
    float rot = t * 1.5;
    float angleDiff = mod(theta - rot, 6.2831853);
    float sweep = exp(-uSweepFade * angleDiff);
    float rings = smoothstep(0.01, 0.03, abs(fract(r * uRings) - 0.5));
    vec3 col = vec3(0.0, 1.0, 0.4) * (sweep + (1.0 - rings) * 0.3);
    for(int i = 0; i < 8; i++) {
        if(float(i) >= uBlipCount) continue;
        float blipAngle = hash(vec2(float(i), 1.0)) * 6.2831853;
        float blipDist = 0.2 + hash(vec2(float(i), 2.0)) * 0.3;
        vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
        float d = length(uv - blipPos);
        float blipFlash = smoothstep(0.05, 0.0, d) * (1.0 + audioBoost);
        col += vec3(1.0, 1.0, 1.0) * blipFlash;
    }
    col *= step(r, 0.5);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
