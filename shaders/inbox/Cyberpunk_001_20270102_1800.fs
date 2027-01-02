/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A massive symmetric neon cube gateway pulsates volumetric light trails rushing backward along a deep perspective vanishing corridor.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed * 0.25, 1.0);
    float t = loopProgress * 6.2831853;
    float audioFactor = 0.5 + 0.5 * audioBass;
    
    vec3 ro = vec3(0.0, 0.0, -2.0 + t * 4.0);
    vec3 rd = normalize(vec3(uv, 1.0 - 0.2 * length(uv)));
    
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    float zDist = 0.0;
    for(int i = 0; i < 32; i++) {
        vec3 p = ro + rd * zDist;
        vec3 q = mod(p, 4.0) - 2.0;
        
        float box = max(abs(q.x), max(abs(q.y), abs(q.z))) - (0.8 + 0.2 * audioFactor);
        float dist = abs(box) - 0.04;
        
        if(dist < 0.01) {
            float glowIntensity = (1.0 / (1.0 + dist * dist * 40.0)) * (0.5 + 0.5 * sin(p.z + t));
            accum += glowIntensity;
        }
        zDist += max(abs(dist), 0.08);
        if(zDist > 16.0) break;
    }
    
    vec3 baseCol = primaryColor.rgb;
    col = baseCol * accum * 0.12 * glow;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
