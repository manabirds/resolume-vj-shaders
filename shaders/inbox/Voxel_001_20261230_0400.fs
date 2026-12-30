/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An architectural field of 3D isometric cubes undulates in a sharp diagonal wave across the display.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 15.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 isoCoord = vec2(uv.x + uv.y * 0.58, uv.y * 1.15);
    vec2 id = floor(isoCoord);
    vec2 f = fract(isoCoord) - 0.5;
    float wave = sin(id.x * 0.5 + id.y * 0.5 + t + audioBass * 2.0) * 0.5 + 0.5;
    float height = wave * 0.8 + audioMed * 0.4;
    vec3 col = vec3(0.0);
    float edge = max(abs(f.x), abs(f.y));
    if (edge > 0.42) {
        col = vec3(0.0, 0.85, 1.0) * glow * (height + 0.3);
    } else {
        col = vec3(0.02, 0.03, 0.07) * (1.0 - height * 0.5);
    }
    col += vec3(1.0, 0.1, 0.6) * smoothstep(0.35, 0.45, edge) * height;
    gl_FragColor = vec4(col, 1.0);
}
