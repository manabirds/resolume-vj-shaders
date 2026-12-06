/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "depth",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    }
  ]
}*/

vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.2;
    
    float d_dist = length(uv);
    float angle = atan(uv.y, uv.x);
    angle += twist * sin(d_dist * 3.0 - t);
    
    float segments = density;
    float a_step = 6.28318 / segments;
    angle = mod(angle, a_step) - a_step * 0.5;
    
    vec2 q = vec2(cos(angle), sin(angle)) * d_dist;
    
    vec3 finalColor = vec3(0.0);
    vec2 p = uv;
    
    for (float i = 0.0; i < 3.0; i++) {
        p = fract(p * scale * 0.5) - 0.5;
        
        float r = length(p) * exp(-length(uv));
        
        vec3 col = palette(length(uv) + i*0.3 + hueShift + t*0.1, 
                           vec3(0.5,0.5,0.5), 
                           vec3(0.5,0.5,0.5), 
                           vec3(1.0,1.0,1.0), 
                           vec3(0.0,0.33,0.67));
        
        r = sin(r*8.0 + t*depth) / 8.0;
        r = abs(r);
        r = pow(0.01 / r, 1.2);
        
        finalColor += col * r;
    }
    
    finalColor *= glowIntensity * smoothstep(1.0, 0.2, d_dist);
    
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}