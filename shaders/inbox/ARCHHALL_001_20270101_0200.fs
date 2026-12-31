/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Symmetrical futuristic neon arches recede infinitely into a dark vanishing point above a glossy wet mirror floor reflecting light cascades.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioLowSh = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioMidSh = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.01, 0.02, 0.04);
    if (uv.y < 0.0) {
        uv.y = -uv.y + uReflectBlur * sin(uv.x * 20.0 + t);
    }
    float z = 1.0 / (abs(uv.y) + 0.05);
    float x = uv.x * z;
    float tunnel = fract(z * uArchSpacing - t * 2.0);
    float archEdge = abs(abs(x) - 1.2);
    float arch = smoothstep(0.08, 0.02, archEdge) * step(tunnel, 0.2);
    vec3 neon = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.6), sin(z * 0.2 + t) * 0.5 + 0.5);
    col += neon * arch * (1.0 + audioLowSh + audioMidSh) * uGlow;
    col *= exp(-z * 0.1 * uFogDensity);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
