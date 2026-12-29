/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Iridescent liquid light gradients refracted through vertical fluted ribbed glass pillars for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define PI 3.14159265359
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    float ribPhase = fract(uv.x * uRibs);
    float normal = sin(ribPhase * 2.0 * PI);
    float refractOffset = normal * uRefraction;
    vec2 warpedUV = uv + vec2(refractOffset, 0.0);
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float flow = warpedUV.y * 2.0 + t + audio * 2.0;
    vec3 col = vec3(
        sin(flow * uIridescence) * 0.5 + 0.5,
        sin(flow * uIridescence + 2.094) * 0.5 + 0.5,
        sin(flow * uIridescence + 4.188) * 0.5 + 0.5
    );
    col *= (0.7 + 0.3 * abs(normal));
    col += vec3(pow(abs(normal), 4.0)) * 0.6;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
