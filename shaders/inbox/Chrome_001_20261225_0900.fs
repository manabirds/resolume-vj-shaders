/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "liquidScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "specular", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float wave = sin(uv.x * liquidScale + t) + cos(uv.y * liquidScale - t);
    vec2 normal = vec2(cos(wave), sin(wave)) * 0.5;
    float spec = pow(max(0.0, dot(normal, vec2(0.707, 0.707))), 16.0) * specular;
    vec3 col = vec3(0.5, 0.7, 0.9) + vec3(sin(wave + hueShift * 6.28), cos(wave), sin(wave * 0.5)) * spec;
    col += vec3(0.2, 0.5, 0.8) * audioMid;
    col /= (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
