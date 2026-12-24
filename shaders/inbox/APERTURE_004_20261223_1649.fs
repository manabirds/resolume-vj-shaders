/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter with logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float openAmt = max(uOpenAmount + bass * 0.15, 0.35);
    float sector = 6.2831853 / uBlades;
    float st = mod(theta, sector) - sector * 0.5;
    
    float bladeEdge = abs(st) - (openAmt * 0.5);
    float bladeLine = smoothstep(0.02, 0.0, abs(bladeEdge)) / max(fwidth(bladeEdge), 1e-4);
    
    float ticks = sin(theta * uTickDensity + t * 2.0);
    float ring = smoothstep(0.03, 0.0, abs(r - openAmt)) * max(ticks, 0.0);
    
    float glow = uGlow * (1.0 + bass);
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 1.0) * bladeLine * 0.8 * glow;
    col += vec3(0.8, 0.9, 1.0) * ring * glow;
    col += vec3(0.2, 0.4, 1.0) * smoothstep(0.7, 0.0, r) * 0.2;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
