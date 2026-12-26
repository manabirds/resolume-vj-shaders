/*{ "ISFVSN": "2.0", "DESCRIPTION": "Sharp faceted crystal refraction patterns fill the full frame with prismatic diamond sparkles and clean geometric light bending across internal planes.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec2 p = uv * uScale;
    float n = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t);
    vec3 col = vec3(0.0);
    for(int i=0; i<3; i++) {
        float shift = float(i) * uDispersion;
        vec2 q = p + vec2(shift, -shift);
        float f = abs(sin(q.x * 3.0 + q.y * 3.0 + t));
        col[i] = pow(f, 3.0) * uSparkle;
    } 
    col += vec3(0.1, 0.3, 0.6) * (1.0 - length(uv));
    col *= (1.0 + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.5);
    gl_FragColor = vec4(col, 1.0);
}
