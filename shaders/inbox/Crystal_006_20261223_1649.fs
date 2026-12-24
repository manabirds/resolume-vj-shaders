/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Dazzling prismatic crystal facets with RGB chromatic dispersion and caustic light rays.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCaustic", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 hash22(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.5, 6.2831853);
    float audioP = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.5;
    
    // Simplified 2D Voronoi Facets
    vec2 n = floor(uv);
    vec2 f = fract(uv);
    
    float mDist = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.5 * sin(t + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < mDist) {
                mDist = d;
            }
        }
    }
    
    float facet = sqrt(mDist);
    
    // Chromatic Dispersion RGB Split
    vec3 col = vec3(
        sin(facet * 10.0 - uDispersion + audioP),
        sin(facet * 10.0),
        sin(facet * 10.0 + uDispersion - audioP)
    ) * 0.5 + 0.5;
    
    col *= smoothstep(0.8, 0.1, facet) * uCaustic;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
