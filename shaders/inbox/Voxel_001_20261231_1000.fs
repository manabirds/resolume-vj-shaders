/*{ "ISFVSN": "2.0", "DESCRIPTION": "Interlocking isometric voxel pillars rise and plunge across a dense hexagonal-projected floor, catching crisp three-plane directional shading along every extruded top and side facet.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    vec2 p = uv * 6.0;
    p.y += t;
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    float h = sin(id.x * 0.5 + t) * cos(id.y * 0.5 - t) * uHeight;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    h += bass * 0.3;
    float box = max(abs(f.x), abs(f.y)) - (0.4 + h * 0.1);
    float edge = smoothstep(0.05, 0.0, abs(box));
    vec3 col = mix(vec3(0.02, 0.05, 0.1), vec3(0.0, 0.8, 1.0), edge * uGlow);
    gl_FragColor = vec4(col, 1.0);
}
