/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Towering monolithic steel girders reciprocate slowly in a dark industrial corridor while sharp point lights rake across heavy brushed-metal surface normals.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "gateTravel", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float bass = shapedFft(audioBass, TIME, 1.0);
    
    vec3 ro = vec3(0.0, 0.0, -3.5);
    vec3 rd = normalize(vec3(uv * 1.2, 1.0));
    
    vec3 col = vec3(0.0);
    float d = 0.0;
    float tMax = 12.0;
    
    for(int i = 0; i < 36; i++) {
        vec3 p = ro + rd * d;
        // Safe zone central keep out
        if(length(p.xy) < 0.6) {
            d += 0.2;
            if(d > tMax) break;
            continue;
        }
        
        float piston = sin(t * 2.0 + p.z * 0.5) * gateTravel * (0.8 + 0.5 * bass);
        vec3 bp = p;
        bp.z = mod(bp.z + TIME * 0.8, 4.0) - 2.0;
        bp.y += piston;
        
        float boxDist = sdBox(bp, vec3(scale * 0.4, scale * 0.6, 0.3));
        float frameDist = sdBox(abs(bp) - vec3(1.2, 1.2, 0.0), vec3(0.1, 0.1, 0.4));
        
        float dist = min(boxDist, frameDist);
        
        if(dist < 0.005) {
            vec3 lightPos = vec3(sin(t) * 2.5, cos(t * 0.7) * 2.5, -1.0);
            vec3 lDir = normalize(lightPos - p);
            vec3 n = normalize(vec3(
                sdBox(bp + vec3(0.01, 0, 0), vec3(scale*0.4, scale*0.6, 0.3)) - dist,
                sdBox(bp + vec3(0, 0.01, 0), vec3(scale*0.4, scale*0.6, 0.3)) - dist,
                sdBox(bp + vec3(0, 0, 0.01), vec3(scale*0.4, scale*0.6, 0.3)) - dist
            ));
            
            float diff = max(dot(n, lDir), 0.0);
            vec3 h = normalize(lDir - rd);
            float spec = pow(max(dot(n, h), 0.0), 32.0);
            
            vec3 baseCol = mix(vec3(0.1, 0.12, 0.15), vec3(0.8, 0.1, 0.2), step(0.9, fract(p.z)));
            col = baseCol * (diff * 0.8 + 0.2) + vec3(1.0, 0.4, 0.2) * spec * specularGlow * 1.5;
            col *= exp(-0.15 * d);
            break;
        }
        
        d += dist;
        if(d > tMax) break;
    }
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
