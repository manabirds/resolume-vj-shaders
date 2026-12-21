/*{ "ISFVSN": "2.0", "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime VJ visual with glossy spherical environment reflections.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uReflect", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
float noise10(vec2 p) {
return sin(p.x * 3.0 + sin(p.y * 2.0));
}
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
float n = noise10(uv + t);
float n2 = noise10(uv * 2.0 - t);
vec3 normal = normalize(vec3(n, n2, 1.0));
vec3 col = vec3(0.5 + 0.5 * normal * uReflect);
col += vec3(0.2, 0.8, 1.0) * audio * 0.5;
gl_FragColor = vec4(col, 1.0);
}
