/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric shockwave rings and symmetric rotating beams erupt outward from a blazing star core, leaving wide negative space for layer overlays across the pitch-black field.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * speed, 8.0);
    vec3 col = vec3(0.0);
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float wave = pow(max(sin(r * uRingFreq - t * 3.0), 0.0), 8.0);
    float beam = pow(abs(cos(theta * uBeamCount - t)), uBeamTightness);
    col += vec3(0.2, 0.8, 1.0) * wave * (1.0 + bass * 2.0);
    col += vec3(0.9, 0.9, 1.0) * beam * 0.5;
    col += vec3(1.0, 0.5, 0.2) * (0.01 / max(r, 0.001)) * (1.0 + bass);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
