/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Iridescent light ripples cascade across the plane via multi-octave trigonometric domain warping, splitting RGB channels into sharp chromatic dispersion threads.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.25, 8.0) * 0.785398;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec2 p = uv * uScale;
    p += vec2(cos(t), sin(t)) * 0.4;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float dispOffset = float(i - 1) * uDispersion * (1.0 + bass * 2.0);
        vec2 q = p + vec2(dispOffset);
        float d = 0.0;
        vec2 z = q;
        for (int j = 0; j < 3; j++) {
            z += sin(z.yx * uWarp + t + float(j)) * 0.5;
            d += abs(sin(z.x + z.y));
        }
        d = d / 3.0;
        float intensity = pow(1.0 / (abs(d - 0.5) + 0.01), uGlow);
        if (i == 0) col.r += intensity;
        if (i == 1) col.g += intensity * 0.9;
        if (i == 2) col.b += intensity * 1.1;
    }
    
    col *= 0.15;
    col += vec3(0.05, 0.12, 0.25) * max(0.0, 1.0 - r * 1.5);
    col = col / (1.0 + col);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
