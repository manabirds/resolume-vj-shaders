/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Polygonal gemstone facets split ambient light into vibrant chromatic dispersion rays, casting razor-sharp caustic web patterns across a dark crystalline floor.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 hash22(vec2 p) {
    vec3 a = fract(p.xyx * vec3(123.34, 234.34, 345.65));
    a += dot(a, a + 34.45);
    return fract(vec2(a.x * a.y, a.y * a.z));
}
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.3, 8.0);
    float audioBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    vec2 p = uv * uScale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    float minDist = 8.0;
    for(int j=-1; j<=1; j++) {
        for(int i=-1; i<=1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < minDist) {
                minDist = d;
            }
        }
    }
    float caustic = pow(1.0 - sqrt(minDist), 3.0) * (1.5 + audioBoost);
    vec3 col = vec3(0.1, 0.6, 1.0) * caustic;
    col.r += sin(minDist * 10.0 + t) * uDispersion * caustic;
    col.b -= cos(minDist * 10.0 - t) * uDispersion * caustic;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
