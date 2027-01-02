/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing radar sweep beam rotates across concentric range rings, illuminating ephemeral target blips against a dark scope.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float rings = abs(sin(r * uRings * 3.141593));
    float ringLine = smoothstep(0.05, 0.0, rings);
    
    float sweepAngle = -t * 1.5;
    float angleDiff = mod(theta - sweepAngle, 6.2831853);
    float sweep = exp(-uSweepFade * angleDiff);
    
    float blip = 0.0;
    for (int i = 0; i < 8; i++) {
        if (float(i) >= uBlipCount) continue;
        float bt = float(i) * 0.8;
        vec2 bPos = vec2(cos(bt * 2.0), sin(bt * 1.5)) * 0.35;
        blip += smoothstep(0.04, 0.0, length(uv - bPos)) * max(0.0, 1.0 - angleDiff * 2.0);
    }
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.8;
    vec3 col = vec3(0.0, 0.9, 0.5) * (ringLine * 0.5 + sweep + blip * (1.0 + audioBoost));
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
