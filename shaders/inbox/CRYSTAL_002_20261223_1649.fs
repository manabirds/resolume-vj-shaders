/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Dazzling Prismatic Crystal & Diamond Facet VJ visual with chromatic dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define PI 3.14159265359
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 p = uv * uScale;
    mat2 rot = mat2(cos(t * 0.3), -sin(t * 0.3), sin(t * 0.3), cos(t * 0.3));
    p = rot * p;
    vec2 n = floor(p);
    vec2 f = fract(p);
    float mDist = 8.0;
    vec2 mPoint = vec2(0.0);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(t + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < mDist) {
                mDist = d;
                mPoint = r;
            }
        }
    }
    float audio = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
    float facet = smoothstep(0.0, 0.8, sqrt(mDist));
    vec3 col = vec3(0.0);
    col.r = sin(facet * 12.0 + t) * 0.5 + 0.5;
    col.g = sin(facet * 12.0 + t + 2.094) * 0.5 + 0.5;
    col.b = sin(facet * 12.0 + t + 4.188) * 0.5 + 0.5;
    col *= (1.0 - facet) * (1.2 + audio * 1.5);
    col += vec3(pow(1.0 - sqrt(mDist), 4.0)) * vec3(0.8, 0.9, 1.0);
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
