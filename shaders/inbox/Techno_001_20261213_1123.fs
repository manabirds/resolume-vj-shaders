/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "plateBevel", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.75, 0.8, 0.85, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.05, 1.0] },
    { "NAME": "hazardStripe", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec3 lightDir = normalize(vec3(cos(t * 0.5), 0.8, 0.6));
    vec3 col = vec3(0.0);
    
    // Heavy blast gate reciprocating sliding motion
    float slide = (0.5 + 0.5 * sin(t)) * 0.35 + 0.15 * audioBass;
    
    // Left and Right Brutalist Monolith Plates
    vec2 pLeft = uv - vec2(-gateWidth - slide, 0.0);
    vec2 pRight = uv - vec2(gateWidth + slide, 0.0);
    
    float dLeft = sdBox(pLeft, vec2(0.5, 0.9));
    float dRight = sdBox(pRight, vec2(0.5, 0.9));
    float dMonolith = min(dLeft, dRight);
    
    if (dMonolith < 0.0) {
        vec2 n2d = normalize(vec2(dFdx(dMonolith), dFdy(dMonolith)) + 0.0001);
        vec3 norm = normalize(vec3(n2d, 0.6));
        
        float diff = clamp(dot(norm, lightDir), 0.0, 1.0);
        float spec = pow(clamp(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 16.0);
        
        vec3 plateCol = steelColor.rgb * (diff * 0.55 + 0.15) + vec3(spec * 0.45);
        
        // Industrial Hazard Stripes on bevels
        if (hazardStripe > 0.01 && abs(dMonolith) < plateBevel * 2.0) {
            float stripe = step(0.5, fract((uv.x + uv.y) * 12.0));
            plateCol = mix(plateCol, vec3(stripe * 0.9, stripe * 0.7, 0.0), 0.7);
        }
        col += plateCol;
    }
    
    // Center Laser Curtain Emitter
    float laserBeams = pow(abs(cos(uv.y * 30.0 + t * 4.0)), 24.0);
    float laserMask = smoothstep(0.05, 0.0, abs(uv.x));
    col += laserColor.rgb * laserBeams * (1.2 + 0.8 * audioHigh) * laserMask;
    
    // Edge indicator neon rim
    float rimEdge = abs(dMonolith);
    col += laserColor.rgb * (0.006 / (rimEdge + 0.006)) * 0.5;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
