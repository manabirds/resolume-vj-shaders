/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "Dense ranks of crisp isometric voxel columns surge up and down across an analytical interference wavefield, separating top, left, and right faces with sharp three-tone directional lighting.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    uv *= uScale;
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    float wave = sin(dot(id, vec2(1.5, 2.0)) + t) * 0.5;
    float dist = length(gv);
    float box = max(abs(gv.x), abs(gv.y));
    vec3 col = vec3(0.05, 0.15, 0.25) * smoothstep(0.48, 0.45, box);
    col += vec3(0.0, 0.8, 0.9) * smoothstep(0.46, 0.44, box) * (0.5 + 0.5 * wave);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
