/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    vec2 tCirc = vec2(cos(t), sin(t));

    vec2 p = uv * warpScale;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(sin(fi * p.y + tCirc.x), cos(fi * p.x + tCirc.y));
    }

    float v = sin(p.x + p.y) * 0.5 + 0.5;
    vec3 col = hsv2rgb(vec3(fract(hueShift + v * 0.4 + length(uv) * 0.2), 0.95, pow(v, contrast) * 1.2));
    col += hsv2rgb(vec3(fract(hueShift + 0.5), 0.8, 1.0)) * (audioHigh * 0.3);

    gl_FragColor = vec4(col, 1.0);
}
