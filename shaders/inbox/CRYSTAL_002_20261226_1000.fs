/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Sharp Voronoi crystal facets tilt subtly across a close-up gemstone mosaic, splitting sweeping light rays into crisp prismatic edge refractions and sparkling diamond pinpoints. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 n = floor(p);
    vec2 f = fract(p);
    float d1 = 8.0, d2 = 8.0;
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
            o = 0.5 + 0.42 * sin(t + 6.2831853 * o);
            float d = length(g + o - f);
            if (d < d1) {
                d2 = d1;
                d1 = d;
            } else if (d < d2) {
                d2 = d;
            }
        }
    }
    
    float edge = d2 - d1;
    vec3 col = mix(vec3(0.02, 0.05, 0.12), vec3(0.1, 0.7, 0.9), smoothstep(0.0, 0.3, edge));
    col += vec3(1.0, 0.9, 0.8) * pow(1.0 - edge, 4.0) * uSparkle;
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
