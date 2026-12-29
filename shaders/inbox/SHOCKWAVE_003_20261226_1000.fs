/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Tilted elliptical Mach-cone shockfronts sweep diagonally across the frame, leaving sharp diffraction-spike wakes and chromatic phase splits against wide pitch-black margins. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv += vec2(0.2, -0.1);
    float t = mod(TIME * uSpeed, 8.0);
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv * vec2(1.4, 0.8));
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phase = mod(t - float(i) * 0.7 + kick * 0.3, 3.0);
            float radius = phase * 0.4 + 0.05;
            float spike = sin(atan(uv.y, uv.x) * 8.0) * uJaggedness;
            float d = abs(r - radius - spike);
            
            vec3 rgbW = vec3(
                smoothstep(0.02, 0.0, d - uDispersion),
                smoothstep(0.02, 0.0, d),
                smoothstep(0.02, 0.0, d + uDispersion)
            );
            col += rgbW * (1.0 / (phase + 0.3)) * (1.0 + kick * 1.5);
        }
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
