/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant high-saturation neon vortex flow.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/

vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;
    
    st *= zoom;
    float r = length(st);
    float a = atan(st.y, st.x);
    
    // Twist coordinate space
    a += sin(r * twist - t) * 0.8;
    vec2 uv = vec2(cos(a), sin(a)) * r;
    
    vec3 finalColor = vec3(0.0);
    float weightSum = 0.0;
    
    // Domain warped noise rings
    for (float i = 1.0; i <= 8.0; i += 1.0) {
        if (i > complexity) break;
        
        uv.x += sin(uv.y * i + t * 0.5) * 0.3;
        uv.y += cos(uv.x * i + t * 0.3) * 0.3;
        
        float dist = abs(sin(length(uv) * 4.0 - t * 1.5 + i * 0.5));Object d;
        dist = pow(0.01 / max(dist, 0.001), 1.2);
        
        vec3 col = palette(length(st) * 0.5 + i * 0.15 + hueShift, 
                           vec3(0.5, 0.5, 0.5), 
                           vec3(0.5, 0.5, 0.5), 
                           vec3(1.0, 1.0, 1.0), 
                           vec3(0.0, 0.33, 0.67));
                           
        finalColor += col * dist;
    }
    
    finalColor *= glowIntensity * 0.4;
    
    // Saturation enhancement
    float gray = dot(finalColor, vec3(0.299, 0.587, 0.114));
    finalColor = mix(vec3(gray), finalColor, saturation);
    
    // Highlight compression
    finalColor = finalColor / (1.0 + finalColor * 0.5);
    
    gl_FragColor = vec4(finalColor, 1.0);
}