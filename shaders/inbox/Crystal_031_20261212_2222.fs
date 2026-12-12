/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.7, 1.0, 1.0] } ] }*/
vec3 hash3(vec3 p) {
    p = vec3(dot(p, vec3(127.1, 311.7, 74.7)), dot(p, vec3(269.5, 183.3, 246.1)), dot(p, vec3(113.5, 271.9, 124.6)));
    return fract(sin(p) * 43758.5453123);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    float cAngle = cos(t * 0.25);
    float sAngle = sin(t * 0.25);
    mat2 rot = mat2(cAngle, -sAngle, sAngle, cAngle);
    uv *= rot;
    
    vec2 p = uv * facetScale;
    vec3 p3 = vec3(p, t * 0.2);
    vec3 f = floor(p3);
    vec3 fr = fract(p3);
    
    float minDist = 8.0;
    vec3 minPt = vec3(0.0);
    for(int k=-1; k<=1; k++) {
        for(int j=-1; j<=1; j++) {
            for(int i=-1; i<=1; i++) {
                vec3 b = vec3(float(i), float(j), float(k));
                vec3 r = b - fr + hash3(f + b);
                float d = dot(r, r);
                if(d < minDist) {
                    minDist = d;
                    minPt = r;
                }
            }
        }
    }
    
    float edge = 1.0 - smoothstep(0.0, 0.15, minDist);
    float facetVal = sin(minDist * 12.0 + t) * 0.5 + 0.5;
    
    float rChannel = sin(minPt.x * 10.0 + t + dispersion) * 0.5 + 0.5;
    float gChannel = sin(minPt.y * 10.0 + t) * 0.5 + 0.5;
    float bChannel = sin(minPt.z * 10.0 + t - dispersion) * 0.5 + 0.5;
    
    vec3 col = vec3(rChannel, gChannel, bChannel) * facetVal;
    col += edge * primaryColor.rgb * 1.5;
    
    float audioBoost = 1.0 + audioBass * 0.5;
    col *= glowIntensity * audioBoost;
    
    vec3 finalColor = mix(col, hsv2rgb(vec3(hueShift + length(uv)*0.2, 0.8, 1.0)), 0.3);
    float mask = smoothstep(0.8, 0.2, length(uv));
    finalColor *= mask;
    
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}
