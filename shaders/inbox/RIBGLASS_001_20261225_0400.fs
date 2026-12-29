/*{ "ISFVSN": "2.0", "CATEGORIES": [ "RIBGLASS" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float ribCoord = uv.x * uRibs + sin(t + uv.y * 3.0) * 0.5;
    float ribFract = fract(ribCoord) - 0.5;
    float normal = ribFract * 2.0;
    float refractOffset = normal * (uRefraction + audio * 0.1);
    vec2 sampleUV = uv + vec2(refractOffset, sin(t * 0.5) * 0.1);
    float wave = sin(sampleUV.x * 4.0 + t) * cos(sampleUV.y * 4.0 - t);
    vec3 col = vec3(
        sin(wave * uIridescence + t + 0.0),
        sin(wave * uIridescence + t + 2.094),
        sin(wave * uIridescence + t + 4.188)
    ) * 0.5 + 0.5;
    col += vec3(0.1, 0.2, 0.4) * (1.0 - abs(normal));
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
