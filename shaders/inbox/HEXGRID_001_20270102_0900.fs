/*{ "ISFVSN": "2.0", "DESCRIPTION": "A tilted expanse of razor-sharp glowing hexagonal cell outlines fades smoothly into pitch-black horizon space as concentric energy waves ignite sequential ring clusters across the plane.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv;
    vec2 h = vec2(1.0, 1.73205);
    vec2 a = mod(p, h) - h * 0.5;
    vec2 b = mod(p - h * 0.5, h) - h * 0.5;
    vec2 g = dot(a, a) < dot(b, b) ? a : b;
    float hexDist = max(abs(g.x), dot(abs(g), normalize(vec2(1.0, 1.73205))));
    float wave = sin(length(uv) - t * 2.0 + audioMid * 3.0);
    float edge = smoothstep(uEdgeWidth, uEdgeWidth - 0.02, hexDist) * (0.5 + 0.5 * wave);
    vec3 col = vec3(0.0, 0.7, 1.0) * edge;
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
