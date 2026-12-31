/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An intricate rotating mosaic of sacred geometric polygons and nested lotus petals unfurls endless crystalline fractal depth.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.4, 8.0);
    float ang = atan(uv.y, uv.x) + t;
    float r = length(uv) * uScale;
    float bass = shapeAudio(audioBass) * uAudioGain;
    float k = abs(mod(ang, 1.04719755) - 0.523598775);
    float pat = sin(r * 4.0 - t * 2.0 + k * 6.0 + bass * 2.0);
    float line = smoothstep(0.02, 0.0, abs(pat));
    vec3 col = vec3(0.0, 0.7, 1.0) * line * uGlow * (1.0 + bass);
    col += vec3(1.0, 0.1, 0.8) * smoothstep(0.9, 1.0, sin(r * 2.0 - t)) * 0.5;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
