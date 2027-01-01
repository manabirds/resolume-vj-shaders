/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Liquid Y2K mercury slime ripples across the surface, reflecting iridescent environmental gradient hues.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "audioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed * 0.3, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.5) * audioGain;
    float n1 = sin(uv.x * 4.0 + t) * cos(uv.y * 4.0 - t);
    float n2 = sin(length(uv) * 6.0 - t * 2.0);
    float height = n1 + n2 * 0.5 + bass * 0.2;
    vec3 normal = normalize(vec3(cos(uv.x * 4.0 + t), sin(uv.y * 4.0 - t), 0.5));
    vec3 ref = reflect(vec3(0.0, 0.0, -1.0), normal);
    vec3 irid = thinFilmSpectrum(height + hueShift + ref.x * 0.3);
    vec3 col = mix(vec3(0.7, 0.75, 0.8), irid, 0.6) * glow;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
