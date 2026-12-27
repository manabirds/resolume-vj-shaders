/*{ "ISFVSN": "2.0", "DESCRIPTION": "Luminous stained-glass polygonal cells pulse with internal gradients while electric neon borders glow intensely against pitch-black dividing channels.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    uv *= uScale;
    vec2 n = floor(uv), f = fract(uv);
    float d1 = 8.0, d2 = 8.0;
    vec2 nearestPoint = vec2(0.0);
    
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = 0.5 + 0.5 * sin(t + 6.28318 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < d1) {
                d2 = d1;
                d1 = d;
                nearestPoint = r;
            } else if (d < d2) {
                d2 = d;
            }
        }
    }
    
    float edge = sqrt(d2) - sqrt(d1);
    float audioShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 cellColor = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + length(nearestPoint) * 3.0 + t);
    vec3 neonBorder = vec3(0.0, 0.9, 1.0) * pow(clamp(1.0 - edge * uEdgeGlow, 0.0, 1.0), 2.0);
    
    vec3 col = cellColor * (0.3 + uFacetDepth * (1.0 - sqrt(d1))) + neonBorder * (1.5 + audioShaped);
    gl_FragColor = vec4(col, 1.0);
}
