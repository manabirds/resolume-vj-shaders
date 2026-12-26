/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Radial Voronoi impact-glass fracture veins glow strictly along crisp cell borders, isolating pure pitch-black transparent shards across the view. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec2 polarUv = vec2(r * uScale - t, theta * 2.0 / 3.14159);
    
    vec2 n = floor(polarUv);
    vec2 f = fract(polarUv);
    float d1 = 8.0, d2 = 8.0;
    
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(41.1, 289.7)), dot(n + g, vec2(89.5, 113.3)))) * 43758.5453);
            o = 0.5 + 0.45 * sin(t + 6.28318 * o);
            float dist = length(g + o - f);
            if(dist < d1) {
                d2 = d1;
                d1 = dist;
            } else if(dist < d2) {
                d2 = dist;
            }
        }
    }
    
    float edge = d2 - d1;
    float vein = smoothstep(uCrackWidth, 0.0, edge);
    
    vec3 col = mix(vec3(0.2, 0.8, 1.0), vec3(1.0), vein) * vein * uGlow * 2.0;
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
