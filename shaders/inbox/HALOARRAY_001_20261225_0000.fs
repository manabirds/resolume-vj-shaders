/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic LED Halo Rings", "CATEGORIES": ["HALOARRAY"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed + phase * 6.2831853;
    
    float r = length(uv);
    float ring = abs(sin(r * 10.0 - t));
    float seg = step(0.8, fract(atan(uv.y, uv.x) * uSegCount / 6.283 + t * uChaseSpeed));
    
    vec3 col = vec3(0.0, 0.9, 1.0) * (1.0 - ring) * seg * uGlow;
    col += vec3(1.0, 0.5, 0.0) * shapeAudio(uAudioLow);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
