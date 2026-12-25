/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Prismatic crystal facets with chromatic dispersion and caustic light rays", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 p = uv * facetScale;
    p = mat2(cos(t*0.2), -sin(t*0.2), sin(t*0.2), cos(t*0.2)) * p;
    
    vec2 g = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float d = 1.0;
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 o = vec2(float(x), float(y));
            vec2 r = o + sin(g + o + t) * 0.5 - f;
            d = min(d, dot(r, r));
        }
    }
    
    float caustic = pow(1.0 - sqrt(d), 3.0);
    vec3 col = primaryColor.rgb * caustic * glowIntensity;
    col += vec3(sin(d*10.0 + hueShift*6.28), cos(d*8.0), sin(d*12.0 + t)) * 0.3;
    
    gl_FragColor = vec4(col, 1.0);
}
