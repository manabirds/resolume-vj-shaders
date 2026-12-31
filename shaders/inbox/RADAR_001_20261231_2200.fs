/*{
"ISFVSN": "2.0",
"TYPE": "SOURCE",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] A polar radar sweep beam rotates across concentric range rings, revealing fading target blips.",
"INPUTS": [
{"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5},
{"NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0},
{"NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0},
{"NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0},
{"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
{"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv) * 2.0;
    float th = atan(uv.y, uv.x);
    if (th < 0.0) th += 6.2831853;
    
    float t = TIME * uSpeed;
    float sweepAngle = mod(t * 2.0, 6.2831853);
    float angleDiff = mod(sweepAngle - th, 6.2831853);
    
    float ring = abs(sin(r * uRings * 3.14159));
    ring = smoothstep(0.05, 0.0, ring);
    
    float sweep = exp(-uSweepFade * angleDiff);
    
    float audioMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float blips = 0.0;
    for(int i=0; i<8; i++) {
        if(float(i) >= uBlipCount) break;
        float seed = float(i) * 1.732;
        vec2 blipPos = vec2(sin(seed * 5.0) * 0.5, cos(seed * 3.0) * 0.5);
        float d = length(uv - blipPos);
        float flash = max(0.0, 1.0 - abs(angleDiff - 0.2) * 5.0);
        blips += smoothstep(0.05, 0.0, d) * flash * (1.0 + audioMod * 3.0);
    }
    
    vec3 col = vec3(0.0, 0.9, 0.5) * ring * 0.5;
    col += vec3(0.0, 1.0, 0.9) * sweep;
    col += vec3(1.0, 1.0, 1.0) * blips;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
