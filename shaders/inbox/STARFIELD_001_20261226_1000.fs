/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Tapered radial comet needles streak outward from a spotless pitch-black central safe zone in surging multi-depth warp waves toward every corner of the frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float safeMask = smoothstep(uSpread, uSpread + 0.1, r);
    
    vec3 col = vec3(0.0);
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 4; i++) {
        float layerId = float(i) + 1.0;
        float angCell = floor(a * 6.0 * uDensity * layerId) / (6.0 * uDensity * layerId);
        float h = hash(angCell * 123.4 + layerId * 56.7);
        
        float speed = (uSpeed + h * 2.0) * (1.0 + 2.0 * bassBoost);
        float pos = fract(TIME * 0.2 * speed + h);
        float radiusTarget = pos * 1.2;
        
        float distToComet = abs(r - radiusTarget);
        float trail = smoothstep(uTrailLength * pos, 0.0, distToComet) * smoothstep(radiusTarget + 0.05, radiusTarget, r);
        
        vec3 cometCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.9, 0.95, 1.0), h);
        col += cometCol * trail * (1.5 - pos * 0.8);
    }
    
    col *= safeMask;
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, l);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
