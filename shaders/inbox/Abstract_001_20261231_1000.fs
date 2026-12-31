/*{ "ISFVSN": "2.0", "DESCRIPTION": "High-saturation liquid plasma ribbons fold and shear across the entire frame inside twin counter-rotating curl-noise currents bathed in vivid electric spectral gradients.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uShear", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec2 q = uv + vec2(sin(t + uv.y * uShear), cos(t - uv.x * uShear)) * 0.3;
    float wave = sin(q.x * 3.0 + t) + cos(q.y * 3.0 - t);
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (wave * 0.2 + vec3(0.0, 0.33, 0.67) + audio * 0.2));
    col *= smoothstep(1.5, 0.5, length(uv));
    gl_FragColor = vec4(col, 1.0);
}
