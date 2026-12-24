/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dazzling Prismatic Crystal & Diamond Facet VJ visual.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uRefract", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159 / 4.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float d = 10.0;
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 offs = vec2(float(x), float(y));
            vec2 n = sin(id + offs + tCircle * 2.0) * 0.5 + 0.5;
            vec2 p = offs + n - gv;
            float len = length(p);
            d = min(d, len);
        }
    }
    
    float audio = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float facet = sin(d * 12.0 - t * 4.0 + audio * 3.0);
    
    vec3 col = palette(d + facet * uRefract + t * 0.1);
    col *= smoothstep(0.8, 0.1, d) * (1.0 + audio * 0.8);
    col += vec3(pow(max(0.0, 1.0 - d), 4.0)) * 1.5;
    
    gl_FragColor = vec4(col, 1.0);
}
