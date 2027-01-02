/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An off-center rotating sweep wedge glides across finely graduated concentric range rings on pure black, briefly illuminating diamond target blips and fading telemetry trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
const float TWO_PI = 6.2831853;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv += vec2(0.15, -0.15);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    if (r < 0.6) {
        float ringDist = abs(fract(r * uRings - 0.5) - 0.5) / uRings;
        float ringMask = smoothstep(0.005, 0.001, ringDist);
        col += vec3(0.0, 0.5, 0.4) * ringMask * 0.5;
        
        float sweepAngle = mod(-t, TWO_PI);
        float angleDiff = mod(theta - sweepAngle, TWO_PI);
        float sweep = exp(-uSweepFade * angleDiff);
        col += vec3(0.0, 1.0, 0.8) * sweep;
        
        for (int i = 0; i < 8; i++) {
            float fi = float(i);
            if (fi < uBlipCount) {
                float blipAngle = (fi + 1.0) * 0.75;
                float blipRadius = 0.15 + 0.08 * mod(fi * 3.7, 3.0);
                vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipRadius;
                float dBlip = length(uv - blipPos);
                float blipGlow = smoothstep(0.02, 0.005, dBlip) * (1.0 + audioFlash * 3.0);
                float recency = exp(-2.0 * mod(sweepAngle - blipAngle, TWO_PI));
                col += vec3(1.0, 1.0, 1.0) * blipGlow * max(recency, 0.2);
            }
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
