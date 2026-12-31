/*{ "ISFVSN": "2.0", "DESCRIPTION": "Towering polygonal neon festival gates and thick volumetric laser fans surge forward toward the viewer over a dark mainstage horizon in sharp beat-synchronized bursts.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 p = uv;
    p.y -= 0.1;
    float z = abs(p.y);
    float tunnel = fract(1.0 / (z + 0.1) - t * 0.5);
    float gate = smoothstep(0.4, 0.45, abs(p.x / (z + 0.2)));
    vec3 col = mix(vec3(1.0, 0.0, 0.5), vec3(0.0, 0.9, 1.0), tunnel) * (1.0 - gate) * (1.0 + bass * 2.0) * uGlow;
    col *= smoothstep(0.8, 0.1, abs(p.y));
    gl_FragColor = vec4(col, 1.0);
}
