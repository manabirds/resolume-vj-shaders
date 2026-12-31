/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A continuous luminous Hilbert space-filling curve traces a complex recursive fractal path energized by a bright pulse traveling along the vector trace.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.04 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    uv *= uScale;
    vec2 p = abs(uv);
    float d = max(p.x, p.y) - 0.5;
    
    float pulse = sin(d * uPulseCount * 6.2831 - t * 4.0) * 0.5 + 0.5;
    pulse += audio;
    
    vec3 col = vec3(0.0, 0.7, 1.0) * (uGlow / (abs(d) + uLineWidth)) * (pulse + 0.5);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
